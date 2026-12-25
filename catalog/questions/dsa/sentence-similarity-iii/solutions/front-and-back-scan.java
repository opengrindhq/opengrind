class Solution {
    public boolean areSentencesSimilar(String sentence1, String sentence2) {
        String[] a = sentence1.split(" ");
        String[] b = sentence2.split(" ");
        if (a.length > b.length) {
            String[] swap = a;
            a = b;
            b = swap;
        }
        // a is the shorter list. Match its words from the start, then the rest of them from the end.
        int m = a.length, n = b.length;
        int front = 0, back = 0;
        while (front < m) {
            String x = a[front], y = b[front];
            if (!x.equals(y)) break;
            front++;
        }
        int rest = m - front; // the words the end still has to match, so none is counted twice
        while (back < rest) {
            int i = m - 1 - back, j = n - 1 - back;
            String x = a[i], y = b[j];
            if (!x.equals(y)) break;
            back++;
        }
        return front + back == m;
    }
}
