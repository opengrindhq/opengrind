class Solution {
    public boolean canConvert(String a, String b, int k) {
        int[] countA = new int[26];
        int[] countB = new int[26];
        for (char ch : a.toCharArray()) countA[ch - 'a']++;
        for (char ch : b.toCharArray()) countB[ch - 'a']++;
        int carry = 0;
        for (int c = 0; c < 26; c++) {
            int avail = countA[c] + carry;
            if (avail < countB[c]) return false;
            int excess = avail - countB[c];
            if (c == 25) return excess == 0;
            if (excess % k != 0) return false;
            carry = excess;
        }
        return true;
    }
}
