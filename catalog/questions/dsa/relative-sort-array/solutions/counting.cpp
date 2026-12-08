#include <vector>
using namespace std;

class Solution {
public:
    vector<int> relativeSortArray(vector<int>& arr1, vector<int>& arr2) {
        vector<int> count(1001, 0);
        for (int v : arr1) count[v]++;
        vector<int> result;
        for (int v : arr2) {
            result.insert(result.end(), count[v], v);
            count[v] = 0;
        }
        for (int v = 0; v <= 1000; v++) {
            result.insert(result.end(), count[v], v);
        }
        return result;
    }
};
