class Solution {
    public int minPalindromeGap(int x) {
        String bits = Integer.toBinaryString(x);
        int n = bits.length();
        int half = (n + 1) / 2;  // an odd length counts its middle bit here

        char[] mirrored = bits.toCharArray();
        for (int i = 0; i < half; i++) {
            int partner = n - 1 - i;
            mirrored[partner] = mirrored[i];
        }
        int total = Integer.parseInt(new String(mirrored), 2);
        if (total > x) return total - x;

        // Add one to the top half, from its last bit leftwards, and keep each partner equal.
        int place = half - 1;
        while (place >= 0 && mirrored[place] == '1') {
            mirrored[place] = mirrored[n - 1 - place] = '0';
            place--;
        }
        if (place < 0) return -1;  // the top half was all ones, so the carry has nowhere to go
        mirrored[place] = mirrored[n - 1 - place] = '1';
        total = Integer.parseInt(new String(mirrored), 2);
        return total - x;
    }
}
