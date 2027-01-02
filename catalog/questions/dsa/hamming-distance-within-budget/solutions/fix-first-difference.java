class Solution {
    public boolean canConvertWithin(String a, String b, int k) {
        String now = b;
        int changes = 0;
        while (!now.equals(a)) {
            int i = 0;
            while (now.charAt(i) == a.charAt(i)) i++;
            now = now.substring(0, i) + a.charAt(i) + now.substring(i + 1);
            changes++;
        }
        return changes <= k;
    }
}
