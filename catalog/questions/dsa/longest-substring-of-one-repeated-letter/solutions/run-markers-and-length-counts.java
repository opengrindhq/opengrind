class Solution {
    private static final int B = 256;
    private int n;
    private byte[] bnd;
    private byte[] blk;
    private int nb;

    public int[] longestRepeating(String s, String queryCharacters, int[] queryIndices) {
        n = s.length();
        char[] chars = s.toCharArray();
        bnd = new byte[n + 1];
        bnd[0] = 1;
        bnd[n] = 1;
        for (int j = 1; j < n; j++)
            if (chars[j] != chars[j - 1]) bnd[j] = 1;
        nb = n / B + 1;
        blk = new byte[nb];
        for (int b = 0; b < nb; b++)
            for (int j = b * B; j < Math.min((b + 1) * B, n + 1); j++)
                if (bnd[j] == 1) {
                    blk[b] = 1;
                    break;
                }
        int[] freq = new int[n + 2];
        int st0 = 0;
        for (int j = 1; j <= n; j++)
            if (bnd[j] == 1) {
                freq[j - st0]++;
                st0 = j;
            }
        PriorityQueue<Integer> heap = new PriorityQueue<>(Collections.reverseOrder());
        for (int L = 1; L <= n; L++)
            if (freq[L] > 0) heap.add(L);

        int[] answers = new int[queryIndices.length];
        for (int q = 0; q < queryIndices.length; q++) {
            int i = queryIndices[q];
            char ch = queryCharacters.charAt(q);
            if (chars[i] != ch) {
                int lo = i > 0 ? i - 1 : 0;
                int hi = i + 1 < n ? i + 1 : n - 1;
                for (int[] run : runsTouching(lo, hi)) freq[run[1] - run[0]]--;
                chars[i] = ch;
                if (i >= 1) setMarker(i, chars[i] != chars[i - 1] ? 1 : 0);
                if (i + 1 <= n - 1) setMarker(i + 1, chars[i + 1] != chars[i] ? 1 : 0);
                for (int[] run : runsTouching(lo, hi)) {
                    int L = run[1] - run[0];
                    if (freq[L] == 0) heap.add(L);
                    freq[L]++;
                }
            }
            while (freq[heap.peek()] == 0) heap.poll();
            answers[q] = heap.peek();
        }
        return answers;
    }

    private int prevMarker(int i) {
        int b = i / B;
        for (int j = i; j >= b * B; j--)
            if (bnd[j] == 1) return j;
        for (int bb = b - 1; bb >= 0; bb--)
            if (blk[bb] == 1) {
                for (int j = Math.min((bb + 1) * B, n + 1) - 1; j >= bb * B; j--)
                    if (bnd[j] == 1) return j;
            }
        return 0;
    }

    private int nextMarker(int i) {
        int j = i + 1;
        int b = j / B;
        int end = Math.min((b + 1) * B, n + 1);
        for (int t = j; t < end; t++)
            if (bnd[t] == 1) return t;
        for (int bb = b + 1; bb < nb; bb++)
            if (blk[bb] == 1) {
                int e = Math.min((bb + 1) * B, n + 1);
                for (int t = bb * B; t < e; t++)
                    if (bnd[t] == 1) return t;
            }
        return n;
    }

    private void setMarker(int j, int v) {
        bnd[j] = (byte) v;
        int bb = j / B;
        blk[bb] = 0;
        for (int t = bb * B; t < Math.min((bb + 1) * B, n + 1); t++)
            if (bnd[t] == 1) {
                blk[bb] = 1;
                break;
            }
    }

    private List<int[]> runsTouching(int lo, int hi) {
        List<int[]> res = new ArrayList<>();
        int st = prevMarker(lo);
        while (st <= hi) {
            int en = nextMarker(st);
            res.add(new int[]{st, en});
            if (en >= n) break;
            st = en;
        }
        return res;
    }
}
