function smallerOnLeft(arr) {
    const left = new Array(arr.length).fill(0);
    const stack = []; // positions whose values rise from bottom to top
    for (let i = 0; i < arr.length; i++) {
        const value = arr[i];
        while (stack.length && arr[stack[stack.length - 1]] >= value) stack.pop();
        if (stack.length) left[i] = arr[stack[stack.length - 1]];
        stack.push(i);
    }
    return left;
}

function smallerOnRight(arr) {
    const right = new Array(arr.length).fill(0);
    const stack = [];
    for (let i = arr.length - 1; i >= 0; i--) {
        const value = arr[i];
        while (stack.length && arr[stack[stack.length - 1]] >= value) stack.pop();
        if (stack.length) right[i] = arr[stack[stack.length - 1]];
        stack.push(i);
    }
    return right;
}

function maxNearestSmallerDiff(arr) {
    const left = smallerOnLeft(arr);
    const right = smallerOnRight(arr);
    let best = 0;
    for (let i = 0; i < arr.length; i++) {
        const difference = Math.abs(left[i] - right[i]);
        best = Math.max(best, difference);
    }
    return best;
}
