class Solution {
public:
    int minimumOneBitOperations(int n) {
        unordered_map<int, int> steps{{n, 0}};
        std::queue<int> queue;
        queue.push(n);
        while (!queue.empty()) {
            int value = queue.front();
            queue.pop();
            int moves = steps[value];
            if (value == 0) return moves;
            int lowest = value & -value;
            int first = value ^ 1;              // flip bit 0
            int second = value ^ (lowest << 1); // flip the bit just above the lowest 1
            for (int nxt : {first, second}) {
                if (!steps.count(nxt)) {
                    steps[nxt] = moves + 1;
                    queue.push(nxt);
                }
            }
        }
        return -1;
    }
};
