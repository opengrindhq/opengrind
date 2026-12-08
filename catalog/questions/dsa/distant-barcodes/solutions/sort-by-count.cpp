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
        int n = row.size(), half = (n + 1) / 2;
        vector<int> result(n);
        for (int i = 0; i < half; i++) result[2 * i] = row[i];
        for (int i = half; i < n; i++) result[2 * (i - half) + 1] = row[i];
        return result;
    }
};
