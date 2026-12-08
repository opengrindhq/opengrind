class Solution {
    public boolean areSentencesSimilar(String sentence1, String sentence2) {
        String[] a = sentence1.split(" ");
        String[] b = sentence2.split(" ");
        if (a.length > b.length) {
            String[] swap = a;
            a = b;
            b = swap;
        }
        int m = a.length;
        int front = 0;
        while (front < m && a[front].equals(b[front])) front++;
        int back = 0;
        while (back < m - front && a[m - 1 - back].equals(b[b.length - 1 - back])) back++;
        return front + back == m;
    }
}
