#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class FreqStack {
    vector<int> items;

public:
    FreqStack() {}

    void push(int val) {
        items.push_back(val);
    }

    int pop() {
        unordered_map<int, int> counts;
        for (int v : items) counts[v]++;
        vector<int> copies;  // copies[i]: how many times items[i] is in the stack
        for (int v : items) copies.push_back(counts[v]);
        int best = *max_element(copies.begin(), copies.end());
        // The last position holding a most frequent value is the one nearest the top.
        int i = (int)items.size() - 1;
        while (copies[i] != best) i--;
        int val = items[i];
        items.erase(items.begin() + i);
        return val;
    }
};
