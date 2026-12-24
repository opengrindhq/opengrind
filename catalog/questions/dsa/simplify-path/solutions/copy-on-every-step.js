function simplifyPath(path) {
    let names = [];
    const parts = path.split("/");
    for (const part of parts) {
        if (part === "" || part === ".") {
            continue;
        }
        if (part === "..") {
            names = names.slice(0, -1); // a new list without the last name; at the root it stays empty
        } else {
            names = [...names, part]; // a new list with this name at the end
        }
    }
    return "/" + names.join("/");
}
