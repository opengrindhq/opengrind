class Solution {
public:
    int hammingWeight(int n) {
        int count = 0;
        for (int position = 0; position < 31; position++) {
            count += (n >> position) & 1;
        }
        return count;
    }
};
