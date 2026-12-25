#include <string>
#include <vector>
using namespace std;

class ArrayWrapper {
    vector<int> nums;

public:
    ArrayWrapper(vector<int>& nums) : nums(nums) {}

    int add(vector<int>& other) {
        // The sum fits in an int: at most 2000 values, each between -10^6 and 10^6.
        int own = 0, theirs = 0;
        for (int x : nums) own += x;
        for (int x : other) theirs += x;
        return own + theirs;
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
