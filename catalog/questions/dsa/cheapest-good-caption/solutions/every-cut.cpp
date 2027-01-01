#include <algorithm>
#include <climits>
#include <cstdlib>
#include <string>
#include <utility>
using namespace std;

class Solution {
    // The cheapest good text for rest, as (cost, text). The first in dictionary order wins a tie.
    pair<long long, string> finish(const string& rest) {
        if (rest.empty()) return {0, ""};
        long long best = LLONG_MAX;
        string bestText;
        int length = rest.size();
        for (int size = 3; size <= length; size++) {
            int left = length - size;
            if (left == 1 || left == 2) continue; // too few letters left to make a run
            string ordered = rest.substr(0, size);
            sort(ordered.begin(), ordered.end());
            char letter = ordered[(size - 1) / 2]; // the middle letter is the cheapest to match
            long long price = 0;
            for (int j = 0; j < size; j++) price += abs(rest[j] - letter);
            string block(size, letter);
            auto [later, tail] = finish(rest.substr(size));
            long long total = price + later;
            string text = block + tail;
            if (total < best || (total == best && text < bestText)) {
                best = total;
                bestText = text;
            }
        }
        return {best, bestText};
    }

public:
    string minCostGoodCaption(string caption) {
        return finish(caption).second;
    }
};
