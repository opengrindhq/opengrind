#include <iterator>
#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int oddEvenJumps(vector<int>& arr) {
        int n = arr.size();
        // Walk from right to left. `first` maps each value to the right to the smallest index that holds it.
        // Its keys stay sorted.
        map<int, int> first;
        vector<int> nextOdd(n, -1), nextEven(n, -1);  // -1 means no jump
        for (int i = n - 1; i >= 0; --i) {
            int v = arr[i];
            auto up = first.lower_bound(v);  // smallest value >= v
            int oddTo = up != first.end() ? up->second : -1;
            auto down = first.upper_bound(v);  // one past the largest value <= v
            int evenTo = down != first.begin() ? prev(down)->second : -1;
            nextOdd[i] = oddTo;
            nextEven[i] = evenTo;
            first[v] = i;  // i is smaller than every index stored so far
        }
        // canOdd[i]: a walk about to make an odd jump from i reaches the end. canEven works the same way.
        vector<bool> canOdd(n, false), canEven(n, false);
        canOdd[n - 1] = canEven[n - 1] = true;
        for (int start = n - 2; start >= 0; --start) {
            int afterOdd = nextOdd[start], afterEven = nextEven[start];
            canOdd[start] = afterOdd >= 0 && canEven[afterOdd];
            canEven[start] = afterEven >= 0 && canOdd[afterEven];
        }
        int good = 0;  // the first jump is always an odd one
        for (int i = 0; i < n; ++i) good += canOdd[i];
        return good;
    }
};
