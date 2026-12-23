class Solution {
    public int repeatedStringMatch(String a, String b) {
        int copies = (b.length() + a.length() - 1) / a.length();
        for (int k = copies; k <= copies + 1; k++) {
            StringBuilder joined = new StringBuilder();
            for (int i = 0; i < k; i++) joined.append(a);
            int start = joined.indexOf(b);
            if (start >= 0) return k;
        }
        return -1;
    }
}
