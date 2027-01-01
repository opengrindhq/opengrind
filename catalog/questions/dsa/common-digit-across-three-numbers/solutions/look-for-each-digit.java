class Solution {
    public int commonDigit(int a, int b, int c) {
        String digitsB = String.valueOf(b), digitsC = String.valueOf(c);
        for (char digit : String.valueOf(a).toCharArray()) { // the answer must be a digit of a
            int placeB = digitsB.indexOf(digit); // -1 when it isn't there
            int placeC = digitsC.indexOf(digit);
            if (placeB >= 0 && placeC >= 0) return digit - '0';
        }
        return -1;
    }
}
