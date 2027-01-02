function nodeGender(n, k) {
    // false: the answer equals the gender of the node we stand on. true: it is the opposite.
    let flipped = false;
    while (n > 1) {
        if (k % 2 === 0) flipped = !flipped;  // a right child, the opposite of its parent
        k = Math.floor((k + 1) / 2);  // the parent's position
        n--;
    }
    return flipped ? 'F' : 'M';
}
