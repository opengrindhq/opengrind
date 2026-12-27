#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> recoverArray(vector<int>& nums) {
        vector<int> values = nums;
        sort(values.begin(), values.end());
        int lowest = values[0];
        vector<int> distinct = values;
        distinct.erase(unique(distinct.begin(), distinct.end()), distinct.end());
        for (int high : distinct) {
            int gap = high - lowest;
            if (gap <= 0 || gap % 2 != 0) continue;
            int k = gap / 2;
            unordered_map<int, int> counts;
            for (int number : values) counts[number]++;
            vector<int> arr;
            bool ok = true;
            for (int value : distinct) {
                int copies = counts[value];
                if (copies == 0) continue;
                int partner = value + 2 * k;
                auto found = counts.find(partner);
                int free = found == counts.end() ? 0 : found->second;
                int left = free - copies;
                if (left < 0) {
                    ok = false;
                    break;
                }
                counts[partner] = left;
                counts[value] = 0;
                for (int t = 0; t < copies; t++) arr.push_back(value + k);
            }
            if (ok) return arr;
        }
        return vector<int>();
    }
};
