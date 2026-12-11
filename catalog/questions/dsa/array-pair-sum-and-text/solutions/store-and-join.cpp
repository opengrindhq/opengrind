#include <string>
#include <vector>
using namespace std;

class ArrayWrapper {
    vector<int> nums;

public:
    ArrayWrapper(vector<int>& nums) : nums(nums) {}

    int add(vector<int>& other) {
        // Both totals fit in an int: at most 1000 values of size at most 10^6 each.
        int total = 0;
        for (int x : nums) total += x;
        for (int x : other) total += x;
        return total;
    }

    string toString() {
        string text = "[";
        for (size_t i = 0; i < nums.size(); i++) {
            if (i > 0) text += ',';
            text += to_string(nums[i]);
        }
        return text + "]";
    }
};
