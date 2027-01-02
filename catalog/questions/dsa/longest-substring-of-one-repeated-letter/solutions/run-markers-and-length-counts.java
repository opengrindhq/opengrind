class Solution {
    private static final int BLOCK = 256;
    private int n;
    // starts[j] is 1 when a run starts at j; starts[n] is an end marker.
    private byte[] starts;
    // blockHasStart[b] is 1 when block b holds a marker.
    private byte[] blockHasStart;
    private int blocks;

    public int[] longestRepeating(String s, String queryCharacters, int[] queryIndices) {
        n = s.length();
        char[] chars = s.toCharArray();
        starts = new byte[n + 1];
        starts[0] = 1;
        starts[n] = 1;
        for (int j = 1; j < n; j++)
            if (chars[j] != chars[j - 1]) starts[j] = 1;
        blocks = n / BLOCK + 1;
        blockHasStart = new byte[blocks];
        for (int b = 0; b < blocks; b++)
            for (int j = b * BLOCK; j < Math.min((b + 1) * BLOCK, n + 1); j++)
                if (starts[j] == 1) {
                    blockHasStart[b] = 1;
                    break;
                }
        // count[length] is how many runs have that length.
        int[] count = new int[n + 2];
        int start = 0;
        for (int j = 1; j <= n; j++)
            if (starts[j] == 1) {
                count[j - start]++;
                start = j;
            }
        PriorityQueue<Integer> heap = new PriorityQueue<>(Collections.reverseOrder());
        for (int length = 1; length <= n; length++)
            if (count[length] > 0) heap.add(length);

        int[] answers = new int[queryIndices.length];
        for (int q = 0; q < queryIndices.length; q++) {
            int i = queryIndices[q];
            char ch = queryCharacters.charAt(q);
            if (chars[i] != ch) {
                int lo = i > 0 ? i - 1 : 0;
                int hi = i + 1 < n ? i + 1 : n - 1;
                List<int[]> oldRuns = runsTouching(lo, hi);
                for (int[] run : oldRuns) count[run[1] - run[0]]--;
                chars[i] = ch;
                if (i >= 1) setMarker(i, chars[i] != chars[i - 1] ? 1 : 0);
                if (i + 1 <= n - 1) setMarker(i + 1, chars[i + 1] != chars[i] ? 1 : 0);
                List<int[]> newRuns = runsTouching(lo, hi);
                for (int[] run : newRuns) {
                    int length = run[1] - run[0];
                    if (count[length] == 0) heap.add(length);
                    count[length]++;
                }
            }
            // A length whose count fell to 0 stays in the heap until it reaches the top.
            while (count[heap.peek()] == 0) heap.poll();
            int longest = heap.peek();
            answers[q] = longest;
        }
        return answers;
    }

    private int runStart(int i) {
        int b = i / BLOCK;
        for (int j = i; j >= b * BLOCK; j--)
            if (starts[j] == 1) return j;
        for (int other = b - 1; other >= 0; other--)
            if (blockHasStart[other] == 1) {
                for (int j = Math.min((other + 1) * BLOCK, n + 1) - 1; j >= other * BLOCK; j--)
                    if (starts[j] == 1) return j;
            }
        return 0;
    }

    private int runEnd(int i) {
        int j = i + 1;
        int b = j / BLOCK;
        int end = Math.min((b + 1) * BLOCK, n + 1);
        for (int t = j; t < end; t++)
            if (starts[t] == 1) return t;
        for (int other = b + 1; other < blocks; other++)
            if (blockHasStart[other] == 1) {
                int e = Math.min((other + 1) * BLOCK, n + 1);
                for (int t = other * BLOCK; t < e; t++)
                    if (starts[t] == 1) return t;
            }
        return n;
    }

    private void setMarker(int j, int v) {
        starts[j] = (byte) v;
        int other = j / BLOCK;
        blockHasStart[other] = 0;
        for (int t = other * BLOCK; t < Math.min((other + 1) * BLOCK, n + 1); t++)
            if (starts[t] == 1) {
                blockHasStart[other] = 1;
                break;
            }
    }

    private List<int[]> runsTouching(int lo, int hi) {
        List<int[]> runs = new ArrayList<>();
        int start = runStart(lo);
        while (start <= hi) {
            int end = runEnd(start);
            runs.add(new int[]{start, end});
            if (end >= n) break;
            start = end;
        }
        return runs;
    }
}
