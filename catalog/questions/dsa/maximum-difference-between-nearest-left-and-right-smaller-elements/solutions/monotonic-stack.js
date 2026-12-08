function maxNearestSmallerDiff(arr) {
    const n = arr.length;
    const left = new Array(n).fill(0);
    const right = new Array(n).fill(0);
    const st = [];
    for (let i = 0; i < n; i++) {
        while (st.length && arr[st[st.length - 1]] >= arr[i]) st.pop();
        if (st.length) left[i] = arr[st[st.length - 1]];
        st.push(i);
    }
    st.length = 0;
    for (let i = n - 1; i >= 0; i--) {
        while (st.length && arr[st[st.length - 1]] >= arr[i]) st.pop();
        if (st.length) right[i] = arr[st[st.length - 1]];
        st.push(i);
    }
    let best = 0;
    for (let i = 0; i < n; i++) best = Math.max(best, Math.abs(left[i] - right[i]));
    return best;
}
