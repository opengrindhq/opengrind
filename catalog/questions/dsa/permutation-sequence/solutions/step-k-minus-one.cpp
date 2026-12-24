#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string getPermutation(int n, int k) {
        vector<int> arrangement;
        for (int digit = 1; digit <= n; digit++) arrangement.push_back(digit);
        for (int position = 2; position <= k; position++) {
            nextArrangement(arrangement);
        }
        string out;
        for (int digit : arrangement) out += to_string(digit);
        return out;
    }

private:
    void nextArrangement(vector<int>& a) {
        int i = (int)a.size() - 2;
        while (a[i] >= a[i + 1]) i--; // the rightmost digit with a larger one after it
        int j = (int)a.size() - 1;
        while (a[j] <= a[i]) j--; // the smallest larger digit to its right
        swap(a[i], a[j]);
        reverse(a.begin() + i + 1, a.end());
    }
};
