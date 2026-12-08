class Solution {
    public int getLucky(String s, int k) {
        StringBuilder digits = new StringBuilder();
        for (char c : s.toCharArray()) digits.append(c - 'a' + 1);
        int total = 0;
        for (char d : digits.toString().toCharArray()) total += d - '0';
        for (int pass = 1; pass < k; pass++) {
            int next = 0;
            for (int v = total; v > 0; v /= 10) next += v % 10;
            total = next;
        }
        return total;
    }
}
