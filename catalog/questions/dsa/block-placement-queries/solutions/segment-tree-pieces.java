class Solution {
    private static void putObstacle(int[] first, int[] last, int[] widest, int size, int pos) {
        int i = pos + size;
        first[i] = pos;
        last[i] = pos;
        for (i /= 2; i > 0; i /= 2) {
            int left = 2 * i, right = 2 * i + 1;
            if (first[left] < 0) {
                first[i] = first[right]; last[i] = last[right]; widest[i] = widest[right];
            } else if (first[right] < 0) {
                first[i] = first[left]; last[i] = last[left]; widest[i] = widest[left];
            } else {
                first[i] = first[left];
                last[i] = last[right];
                widest[i] = Math.max(Math.max(widest[left], widest[right]), first[right] - last[left]);
            }
        }
    }

    public boolean[] getResults(int[][] queries) {
        int top = 2, checks = 0;
        for (int[] q : queries) {
            top = Math.max(top, q[1] + 2);
            if (q[0] == 2) checks++;
        }
        int size = 1;
        while (size < top) size *= 2;
        int[] first = new int[2 * size], last = new int[2 * size], widest = new int[2 * size];
        java.util.Arrays.fill(first, -1);
        java.util.Arrays.fill(last, -1);

        // The start of the line behaves like an obstacle at 0.
        int spot = 0;
        putObstacle(first, last, widest, size, spot);
        boolean[] results = new boolean[checks];
        int next = 0;
        for (int[] q : queries) {
            if (q[0] == 1) {
                spot = q[1];
                putObstacle(first, last, widest, size, spot);
                continue;
            }
            int x = q[1], block = q[2];
            int[] leftNodes = new int[64], rightNodes = new int[64];
            int nLeft = 0, nRight = 0;
            int lo = size, hi = x + 1 + size;
            while (lo < hi) {
                if ((lo & 1) == 1) leftNodes[nLeft++] = lo++;
                if ((hi & 1) == 1) rightNodes[nRight++] = --hi;
                lo >>= 1;
                hi >>= 1;
            }
            int[] nodes = java.util.Arrays.copyOf(leftNodes, nLeft + nRight);
            for (int k = 0; k < nRight; k++) nodes[nLeft + k] = rightNodes[nRight - 1 - k];
            // best is the widest piece so far, and end is the last obstacle so far.
            int best = 0, end = -1;
            for (int node : nodes) {
                if (first[node] < 0) continue;
                best = Math.max(best, widest[node]);
                if (end >= 0) {
                    int gap = first[node] - end;
                    best = Math.max(best, gap);
                }
                end = last[node];
            }
            // The last piece runs from the last obstacle up to x.
            int tail = x - end;
            results[next++] = Math.max(best, tail) >= block;
        }
        return results;
    }
}
