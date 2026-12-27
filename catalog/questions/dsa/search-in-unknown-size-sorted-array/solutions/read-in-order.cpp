#include <stdexcept>
#include <vector>
using namespace std;

class Solution {
public:
    bool at(const vector<int>& values, int i, int& out) {
        try {
            out = values.at(i);
            return true;
        } catch (const out_of_range&) {
            return false;
        }
    }

    int containsValue(vector<int>& values, int k) {
        int i = 0, value = 0;
        while (at(values, i, value) && value < k) i += 1;
        return (at(values, i, value) && value == k) ? 1 : 0;
    }
};
