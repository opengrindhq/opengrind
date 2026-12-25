#include <algorithm>
#include <functional>
#include <queue>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> huffmanCodes(vector<int>& freqs) {
        int n = freqs.size();
        typedef pair<long long, int> Item;
        priority_queue<Item, vector<Item>, greater<Item>> heap;
        for (int i = 0; i < n; i++) heap.push(Item(freqs[i], i));  // one piece per symbol
        vector<int> left(2 * n), right(2 * n);
        int nextId = n;  // ids below n are symbols, the rest are joins
        while (heap.size() > 1) {
            long long weightA = heap.top().first;
            int a = heap.top().second;
            heap.pop();
            long long weightB = heap.top().first;
            int b = heap.top().second;
            heap.pop();
            long long joined = weightA + weightB;
            left[nextId] = a;
            right[nextId] = b;
            heap.push(Item(joined, nextId));
            nextId++;
        }
        vector<string> codes(n);
        vector<pair<int, string>> stack;
        stack.push_back(make_pair(nextId - 1, string("")));  // the last join is the root
        while (!stack.empty()) {
            int node = stack.back().first;
            string path = stack.back().second;
            stack.pop_back();
            if (node < n) {
                codes[node] = path;
            } else {
                stack.push_back(make_pair(left[node], path + "0"));
                stack.push_back(make_pair(right[node], path + "1"));
            }
        }
        return codes;
    }
};
