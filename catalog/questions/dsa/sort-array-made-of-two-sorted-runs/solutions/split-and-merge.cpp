#include <vector>
using namespace std;

class Solution {
public:
    void sortTwoRuns(vector<int>& arr) {
        int n = arr.size();
        int split = n;
        for (int i = 1; i < n; i++) {
            if (arr[i] < arr[i - 1]) {
                split = i;
                break;
            }
        }
        vector<int> first(arr.begin(), arr.begin() + split);
        vector<int> second(arr.begin() + split, arr.end());
        int i = 0, j = 0, k = 0;
        int firstSize = first.size(), secondSize = second.size();
        while (i < firstSize && j < secondSize) {
            if (first[i] <= second[j]) arr[k++] = first[i++];
            else arr[k++] = second[j++];
        }
        while (i < firstSize) arr[k++] = first[i++];
        while (j < secondSize) arr[k++] = second[j++];
    }
};
