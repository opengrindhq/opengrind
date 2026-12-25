#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestAfterOneChange(vector<int>& arr) {
        int n = arr.size();
        vector<int> upTo(n, 1), fromHere(n, 1);
        for (int i = 1; i < n; i++)
            if (arr[i] > arr[i - 1]) upTo[i] = upTo[i - 1] + 1;
        for (int i = n - 2; i >= 0; i--)
            if (arr[i] < arr[i + 1]) fromHere[i] = fromHere[i + 1] + 1;
        int best = *max_element(upTo.begin(), upTo.end());
        for (int i = 0; i < n; i++) {
            // The runs next to position i, once its value is changed.
            int left = i >= 1 ? upTo[i - 1] : 0;
            int right = i + 1 < n ? fromHere[i + 1] : 0;
            if (i >= 1) best = max(best, left + 1);
            if (i + 1 < n) best = max(best, right + 1);
            if (i > 0 && i < n - 1) {
                // An integer must fit strictly between the two neighbours.
                int gap = arr[i + 1] - arr[i - 1];
                if (gap >= 2) best = max(best, left + 1 + right);
            }
        }
        return best;
    }
};
