class Solution {
    public String twosComplement(String s) {
        char[] t = s.toCharArray();
        for (int k = 0; k < t.length; k++) t[k] = t[k] == '0' ? '1' : '0';
        int i = t.length - 1;
        while (i >= 0 && t[i] == '1') { t[i] = '0'; i--; }
        if (i >= 0) t[i] = '1';
        return new String(t);
    }
}
