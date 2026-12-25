class Solution {
    public boolean isBinary(String bits) {
        for (int i = 0; i < bits.length(); i++) {
            char ch = bits.charAt(i);
            if (ch != '0' && ch != '1') return false;
        }
        return true;
    }
}
