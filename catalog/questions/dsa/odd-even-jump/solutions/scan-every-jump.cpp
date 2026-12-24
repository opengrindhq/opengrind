#include <queue>
#include <set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
    // Look at every later index and keep the best destination for this kind of jump. -1 means no jump.
    int nextIndex(const vector<int>& arr, int i, bool odd) {
        int best = -1;
        for (int j = i + 1; j < (int)arr.size(); ++j) {
            if (odd) {
                if (arr[j] >= arr[i] && (best < 0 || arr[j] < arr[best])) best = j;
            } else if (arr[j] <= arr[i] && (best < 0 || arr[j] > arr[best])) {
                best = j;
            }
        }
        return best;
    }

public:
    int oddEvenJumps(vector<int>& arr) {
        int n = arr.size();
        int good = 0;
        for (int start = 0; start < n; ++start) {
            // A state is (index, whether the next jump is odd).
            set<pair<int, bool>> seen = {{start, true}};
            queue<pair<int, bool>> todo;
            todo.push({start, true});
            bool reached = false;
            while (!todo.empty()) {
                auto [i, odd] = todo.front();
                todo.pop();
                if (i == n - 1) {
                    reached = true;
                    break;
                }
                int j = nextIndex(arr, i, odd);
                if (j >= 0 && seen.insert({j, !odd}).second) todo.push({j, !odd});
            }
            good += reached;
        }
        return good;
    }
};
