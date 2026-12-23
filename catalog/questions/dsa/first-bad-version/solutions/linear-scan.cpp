class Solution {
public:
    int firstBadVersion(int n) {
        int version = 1;
        while (true) {
            bool isBad = isBadVersion(version);
            if (isBad) return version;
            version += 1;
        }
    }
};
