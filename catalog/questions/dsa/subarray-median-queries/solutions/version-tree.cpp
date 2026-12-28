#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> subarrayMedians(vector<int>& arr, vector<int>& starts, vector<int>& ends) {
        vector<int> values(arr);
        sort(values.begin(), values.end());
        values.erase(unique(values.begin(), values.end()), values.end());
        int top = (int)values.size() - 1;
        // Node 0 is the empty tree: it is its own left and right child.
        vector<int> left(1, 0), right(1, 0), count(1, 0);
        // Each value makes new nodes for the ranges that hold it, and links to old nodes for the rest.
        vector<int> roots(1, 0);
        for (int v : arr) {
            int pos = (int)(lower_bound(values.begin(), values.end(), v) - values.begin());
            int old = roots.back(), low = 0, high = top;
            roots.push_back((int)count.size());
            while (true) {
                int oldLeft = left[old], oldRight = right[old], oldCount = count[old];
                left.push_back(oldLeft);
                right.push_back(oldRight);
                count.push_back(oldCount + 1);
                if (low == high) {
                    break;
                }
                int middle = (low + high) / 2;
                if (pos <= middle) {
                    left.back() = (int)count.size();  // the node the next pass makes
                    old = oldLeft;
                    high = middle;
                } else {
                    right.back() = (int)count.size();
                    old = oldRight;
                    low = middle + 1;
                }
            }
        }
        vector<int> answers(starts.size());
        for (size_t q = 0; q < starts.size(); q++) {
            int before = roots[starts[q] - 1], upto = roots[ends[q]];
            int length = ends[q] - starts[q] + 1;
            int k = (length + 1) / 2;
            int lo = 0, hi = top;
            while (lo < hi) {
                int mid = (lo + hi) / 2;
                int uptoEnd = count[left[upto]];
                int beforeStart = count[left[before]];
                int inLeft = uptoEnd - beforeStart;
                if (k <= inLeft) {
                    before = left[before];
                    upto = left[upto];
                    hi = mid;
                } else {
                    k -= inLeft;
                    before = right[before];
                    upto = right[upto];
                    lo = mid + 1;
                }
            }
            answers[q] = values[lo];
        }
        return answers;
    }
};
