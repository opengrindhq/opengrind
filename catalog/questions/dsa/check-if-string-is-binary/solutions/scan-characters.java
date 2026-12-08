class Solution {
    public boolean isBinary(String bits) {
        for (int i = 0; i < bits.length(); i++) {
            char c = bits.charAt(i);
            if (c != '0' && c != '1') return false;
        }
        return true;
    }
}
