function simplifyPath(path) {
    const stack = []; // the names kept so far, the newest on top
    const parts = path.split("/");
    for (const part of parts) {
        if (part === "" || part === ".") {
            continue;
        }
        if (part === "..") {
            if (stack.length > 0) { // an empty stack is the root, and nothing is above it
                stack.pop();
            }
        } else {
            stack.push(part);
        }
    }
    return "/" + stack.join("/");
}
