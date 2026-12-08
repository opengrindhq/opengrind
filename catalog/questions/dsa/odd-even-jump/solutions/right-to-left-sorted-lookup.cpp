#include <iterator>
#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int oddEvenJumps(vector<int>& arr) {
        int n = arr.size();
        // Walk from right to left. `first` maps each value to the smallest index that holds it, to the right.
        map<int, int> first;
        vector<int> nextOdd(n, -1), nextEven(n, -1);
        for (int i = n - 1; i >= 0; --i) {
            auto up = first.lower_bound(arr[i]);  // smallest value >= arr[i]
            if (up != first.end()) nextOdd[i] = up->second;
            auto down = first.upper_bound(arr[i]);  // first value above arr[i]
            if (down != first.begin()) nextEven[i] = prev(down)->second;  // largest value <= arr[i]
            first[arr[i]] = i;  // i is smaller than every index stored so far
        }
        vector<bool> canOdd(n, false), canEven(n, false);
        canOdd[n - 1] = canEven[n - 1] = true;
        for (int i = n - 2; i >= 0; --i) {
            if (nextOdd[i] >= 0) canOdd[i] = canEven[nextOdd[i]];
            if (nextEven[i] >= 0) canEven[i] = canOdd[nextEven[i]];
        }
        int count = 0;
        for (int i = 0; i < n; ++i) count += canOdd[i];
        return count;
    }
};
