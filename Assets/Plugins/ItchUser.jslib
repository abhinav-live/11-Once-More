mergeInto(LibraryManager.library, {
    FetchItchUsername: function (gameObjectName, callbackMethodName) {
        var objName = UTF8ToString(gameObjectName);
        var methodName = UTF8ToString(callbackMethodName);

        function queryItch() {
            if (typeof Itch !== "undefined" && typeof Itch.getUserData === "function") {
                Itch.getUserData({
                    onComplete: function (data) {
                        if (data && data.user && data.user.username) {
                            SendMessage(objName, methodName, data.user.username);
                        } else {
                            SendMessage(objName, methodName, "");
                        }
                    },
                    onError: function (err) {
                        SendMessage(objName, methodName, "");
                    }
                });
            } else {
                SendMessage(objName, methodName, "");
            }
        }

        if (typeof Itch !== "undefined") {
            queryItch();
        } else {
            var script = document.createElement("script");
            script.src = "https://static.itch.io/api.js";
            script.onload = queryItch;
            script.onerror = function () {
                SendMessage(objName, methodName, "");
            };
            document.head.appendChild(script);
        }
    }
});