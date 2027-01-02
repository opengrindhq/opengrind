#include <vector>
using namespace std;

class Solution {
public:
    vector<int> leastGreaterElement(vector<int>& arr) {
        int n = (int)arr.size();
        vector<int> result(n, -1);
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int later = arr[j];
                if (later > arr[i] && (result[i] == -1 || later < result[i])) {
                    result[i] = later;
                }
            }
        }
        return result;
    }
};
