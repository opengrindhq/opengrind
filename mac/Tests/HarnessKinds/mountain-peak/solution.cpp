class Solution {
public:
    int peak(MountainArray& arr) {
        int lo = 0, hi = arr.length() - 1;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            if (arr.get(mid) < arr.get(mid + 1)) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
};
