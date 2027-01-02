class Solution {
    public int firstSharedIndex(String a, String b) {
        for (int i = 0; i < a.length(); i++) {
            for (int j = 0; j < b.length(); j++) {
                if (a.charAt(i) == b.charAt(j)) return i;
            }
        }
        return -1;
    }
}
