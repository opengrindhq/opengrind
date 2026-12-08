class Solution extends VersionControl {
    public int firstBad(int n) {
        int v = 1;
        while (!isBadVersion(v)) v++;
        return v;
    }
}
