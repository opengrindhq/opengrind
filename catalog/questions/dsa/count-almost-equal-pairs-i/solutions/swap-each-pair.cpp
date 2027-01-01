#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countPairs(vector<int>& nums) {
        int n = nums.size();
        int count = 0;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int x = nums[i];
                int y = nums[j];
                vector<int> fromX = oneSwap(x);
                vector<int> fromY = oneSwap(y);
                // One swap on either side is enough; a swap on both sides is not allowed.
                if (x == y || contains(fromX, y) || contains(fromY, x)) {
                    count++;
                }
            }
        }
        return count;
    }

private:
    // Every value one swap of two digits can make from x.
    vector<int> oneSwap(int x) {
        string digits = to_string(x);
        int d = digits.size();
        vector<int> made;
        for (int a = 0; a < d - 1; a++) {
            for (int b = a + 1; b < d; b++) {
                string swapped = digits;
                swap(swapped[a], swapped[b]);
                made.push_back(stoi(swapped));
            }
        }
        return made;
    }

    bool contains(const vector<int>& values, int wanted) {
        return find(values.begin(), values.end(), wanted) != values.end();
    }
};
