function deleteMiddleElement(stack) {
    const mid = Math.floor((stack.length - 1) / 2);
    return stack.slice(0, mid).concat(stack.slice(mid + 1));
}
