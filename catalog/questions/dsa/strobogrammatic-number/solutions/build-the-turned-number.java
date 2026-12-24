class Solution {
    public boolean isStrobogrammatic(String num) {
        StringBuilder turned = new StringBuilder();
        for (int i = num.length() - 1; i >= 0; i--) {
            char digit = num.charAt(i);
            char partner = turn(digit);
            if (partner == '?') return false; // this digit can't be turned
            turned.append(partner);
        }
        return turned.toString().equals(num);
    }

    private char turn(char c) {
        switch (c) {
            case '0': return '0';
            case '1': return '1';
            case '6': return '9';
            case '8': return '8';
            case '9': return '6';
            default: return '?';
        }
    }
}
