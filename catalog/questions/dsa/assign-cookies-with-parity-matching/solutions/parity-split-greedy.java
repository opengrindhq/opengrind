class Solution {
    public int maxMatched(int[] g, int[] s) {
        int total = 0;
        for (int parity : new int[]{0, 1}) {
            int[] kids = new int[g.length];
            int kc = 0;
            for (int x : g) if (x % 2 == parity) kids[kc++] = x;
            kids = Arrays.copyOf(kids, kc);
            int[] cookies = new int[s.length];
            int cc = 0;
            for (int x : s) if (x % 2 == parity) cookies[cc++] = x;
            cookies = Arrays.copyOf(cookies, cc);
            Arrays.sort(kids);
            Arrays.sort(cookies);
            int i = 0;
            for (int cookie : cookies)
                if (i < kids.length && cookie >= kids[i]) i++;
            total += i;
        }
        return total;
    }
}
