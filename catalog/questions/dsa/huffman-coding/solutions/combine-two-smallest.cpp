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
        for (int i = 0; i < n; i++) heap.push(Item(freqs[i], i));
        vector<int> left(2 * n), right(2 * n);
        int next = n;
        while (heap.size() > 1) {
            Item a = heap.top(); heap.pop();
            Item b = heap.top(); heap.pop();
            left[next] = a.second;
            right[next] = b.second;
            heap.push(Item(a.first + b.first, next));
            next++;
        }
        vector<string> codes(n);
        vector<pair<int, string>> stack;
        stack.push_back(make_pair(next - 1, string("")));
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
