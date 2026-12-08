class Solution {
    public String smallestStable(String digits, int k) {
        int n = digits.length();
        char[] prefix = digits.substring(0, k).toCharArray();
        StringBuilder out = new StringBuilder();
        for (int i = 0; i < n; i++) out.append(prefix[i % k]);
        String repeated = out.toString();
        if (repeated.compareTo(digits) >= 0) return repeated;
        int j = k - 1;
        while (prefix[j] == '9') { prefix[j] = '0'; j--; }
        prefix[j]++;
        out = new StringBuilder();
        for (int i = 0; i < n; i++) out.append(prefix[i % k]);
        return out.toString();
    }
}
