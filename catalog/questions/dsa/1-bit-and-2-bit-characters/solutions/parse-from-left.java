class Solution {
    public boolean isOneBitCharacter(int[] bits) {
        int last = bits.length - 1;
        int i = 0; // where the next character starts
        while (i < last) {
            int length = 1 + bits[i]; // a 0 stands alone, a 1 takes the next bit too
            i += length;
        }
        return i == last;
    }
}
