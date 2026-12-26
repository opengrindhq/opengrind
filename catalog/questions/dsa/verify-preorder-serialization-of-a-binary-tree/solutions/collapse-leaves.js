function isValidSerialization(preorder) {
    const items = preorder.split(",");
    let collapsed = true;
    while (collapsed && items.length > 1) {
        collapsed = false;
        for (let i = 0; i < items.length - 2; i++) {
            if (items[i] !== "#" && items[i + 1] === "#" && items[i + 2] === "#") {
                items.splice(i, 3, "#");  // a leaf becomes one empty place
                collapsed = true;
                break;
            }
        }
    }
    return items.length === 1 && items[0] === "#";
}
