class Solution {
    public int countFenceWays(int n, int k) {
        if (n == 1) {
            return k; // one post has no last two posts to compare
        }
        long others = k - 1; // the colours that differ from the post before
        // Two posts. same: the last two match. diff: the last two differ. total: both together.
        long same = k, diff = k * others, total = (long) k * k;
        for (int post = 3; post <= n; post++) {
            same = diff; // a match is allowed only after two posts that differ
            diff = total * others; // a different colour is always allowed
            total = same + diff;
        }
        return (int) total;
    }
}
