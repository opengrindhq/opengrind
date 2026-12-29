class Solution {
    public String twosComplement(String s) {
        char[] flipped = new char[s.length()];
        for (int k = 0; k < s.length(); k++) flipped[k] = s.charAt(k) == '0' ? '1' : '0';
        char[] t = flipped.clone();  // the answer starts as the flipped bits
        int i = t.length - 1;
        while (i >= 0 && t[i] == '1') {
            t[i] = '0';
            i--;
        }
        if (i >= 0) t[i] = '1';
        return new String(t);
    }
}
