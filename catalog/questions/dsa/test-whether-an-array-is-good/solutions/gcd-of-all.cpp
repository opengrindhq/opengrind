class Solution {
public:
    bool isGoodArray(vector<int>& nums) {
        int common = 0;
        for (int x : nums) {
            int a = x, b = common;
            while (b > 0) {
                int times = a / b;
                int left = a - times * b;
                a = b;
                b = left;
            }
            common = a;
        }
        return common == 1;
    }
};
