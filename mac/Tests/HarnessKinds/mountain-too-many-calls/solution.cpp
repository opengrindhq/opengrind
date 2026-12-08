class Solution {
public:
    int peak(MountainArray& arr) {
        int i = 0;
        while (arr.get(i) < arr.get(i + 1)) i++;
        return i;
    }
};
