class Solution {
    public boolean canConvertWithin(String a, String b, int k) {
        int mismatches = 0;
        for (int i = 0; i < a.length(); i++) {
            if (a.charAt(i) != b.charAt(i)) mismatches++;
        }
        return mismatches <= k;
    }
}
