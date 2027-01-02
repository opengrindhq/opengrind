class Solution {
    public int greaterNumber(int a, int b) {
        boolean aBelow = a < 0;
        boolean bBelow = b < 0;
        int aSize = Math.abs(a); // how far a is from zero
        int bSize = Math.abs(b);
        int greater;
        if (aBelow && bBelow) {
            greater = aSize <= bSize ? a : b; // both below zero: the nearer one
        } else if (aBelow) {
            greater = b;
        } else if (bBelow) {
            greater = a;
        } else {
            greater = aSize >= bSize ? a : b; // neither below zero: the farther one
        }
        return greater;
    }
}
