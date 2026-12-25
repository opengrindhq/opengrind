#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    vector<int> countValues(vector<int>& arr1) {
        int largest = *max_element(arr1.begin(), arr1.end());
        vector<int> count(largest + 1, 0);  // one counter for each value from 0 to the largest
        for (int v : arr1) count[v]++;
        return count;
    }

public:
    vector<int> relativeSortArray(vector<int>& arr1, vector<int>& arr2) {
        vector<int> left = countValues(arr1);  // left[v]: copies of v that the walk along arr2 has not written
        vector<int> result;
        for (int v : arr2) {
            int copies = left[v];
            result.insert(result.end(), copies, v);
            left[v] = 0;  // written, so the last walk passes over it
        }
        for (int v = 0; v < (int)left.size(); v++) {
            int copies = left[v];  // 0 for a value arr2 used up or arr1 never had
            result.insert(result.end(), copies, v);
        }
        return result;
    }
};
