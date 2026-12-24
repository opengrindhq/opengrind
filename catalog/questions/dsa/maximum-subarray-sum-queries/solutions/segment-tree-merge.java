class Solution {
    // One stretch of the list, summed up in four numbers.
    private static class Node {
        final long total, prefix, suffix, best;

        Node(long total, long prefix, long suffix, long best) {
            this.total = total;
            this.prefix = prefix;
            this.suffix = suffix;
            this.best = best;
        }
    }

    private Node[] tree;
    private int[] arr;

    public long[] maxSubarrayQueries(int[] arr, int[][] queries) {
        this.arr = arr;
        int n = arr.length;
        // The children of a node are at 2 * node and 2 * node + 1.
        tree = new Node[4 * n];
        build(1, 0, n - 1);
        long[] answers = new long[queries.length];
        for (int i = 0; i < queries.length; i++) {
            answers[i] = query(1, 0, n - 1, queries[i][0], queries[i][1]).best;
        }
        return answers;
    }

    // null is a part with nothing of the range in it.
    private Node join(Node a, Node b) {
        if (a == null) return b;
        if (b == null) return a;
        long crossing = a.suffix + b.prefix;
        return new Node(a.total + b.total,
                Math.max(a.prefix, a.total + b.prefix),
                Math.max(b.suffix, b.total + a.suffix),
                Math.max(Math.max(a.best, b.best), crossing));
    }

    private Node build(int node, int lo, int hi) {
        if (lo == hi) {
            long v = arr[lo];
            tree[node] = new Node(v, v, v, v);
            return tree[node];
        }
        int mid = (lo + hi) / 2;
        Node left = build(2 * node, lo, mid);
        Node right = build(2 * node + 1, mid + 1, hi);
        Node joined = join(left, right);
        tree[node] = joined;
        return joined;
    }

    private Node query(int node, int lo, int hi, int l, int r) {
        if (r < lo || hi < l) return null;
        if (l <= lo && hi <= r) return tree[node];
        int mid = (lo + hi) / 2;
        Node left = query(2 * node, lo, mid, l, r);
        Node right = query(2 * node + 1, mid + 1, hi, l, r);
        return join(left, right);
    }
}
