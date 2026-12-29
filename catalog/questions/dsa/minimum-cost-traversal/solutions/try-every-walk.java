class Solution {
    private int[] a, b;
    private int aToB, bToA, n;
    private char[] picks;  // the array picked at each index of the walk being tried
    private int[] paid;    // that walk's total up to and including each index

    public int minCostTraversal(int[] a, int[] b, int aToB, int bToA) {
        this.a = a;
        this.b = b;
        this.aToB = aToB;
        this.bToA = bToA;
        n = a.length;
        picks = new char[n];
        paid = new int[n];
        int best = walk(0);
        return best;
    }

    // The cheapest finished walk that begins with the picks made before index i.
    private int walk(int i) {
        if (i == n) {
            int total = paid[n - 1];
            return total;
        }
        int before = i > 0 ? paid[i - 1] : 0;
        char last = i > 0 ? picks[i - 1] : ' ';

        picks[i] = 'a';
        paid[i] = before + a[i] + (last == 'b' ? bToA : 0);
        int withA = walk(i + 1);

        picks[i] = 'b';
        paid[i] = before + b[i] + (last == 'a' ? aToB : 0);
        int withB = walk(i + 1);
        return Math.min(withA, withB);
    }
}
