#include <vector>
using namespace std;

class Solution {
public:
    int lastIndex(vector<int>& arr, int x) {
        int latest = -1;  // the latest match so far; -1 means none yet
        for (int i = 0; i < (int)arr.size(); i++) {
            if (arr[i] == x) latest = i;  // later than any match before it
        }
        return latest;
    }
};
