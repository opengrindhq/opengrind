class Solution extends VersionControl {
    public int firstBadVersion(int n) {
        int version = 1;
        while (true) {
            boolean isBad = isBadVersion(version);
            if (isBad) return version;
            version += 1;
        }
    }
}
