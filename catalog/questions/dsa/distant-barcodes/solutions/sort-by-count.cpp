#include <algorithm>
#include <map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> rearrangeBarcodes(vector<int>& barcodes) {
        map<int, int> count;
        for (int b : barcodes) count[b]++;
        // (negative count, value): sorting puts the most common barcode first, ties by value.
        vector<pair<int, int>> order;
        for (auto it = count.begin(); it != count.end(); ++it) order.push_back(make_pair(-it->second, it->first));
        sort(order.begin(), order.end());
        vector<int> row;
        for (size_t t = 0; t < order.size(); t++)
            for (int i = 0; i < -order[t].first; i++) row.push_back(order[t].second);
        int n = row.size();
        int half = (n + 1) / 2;  // how many even positions there are
        vector<int> result(n);
        for (int i = 0; i < half; i++) {
            int slot = 2 * i;
            result[slot] = row[i];
        }
        for (int i = half; i < n; i++) {
            int left = i - half;  // row[left] and row[left + 1] are the neighbours
            int slot = 2 * left + 1;
            result[slot] = row[i];
        }
        return result;
    }
};
