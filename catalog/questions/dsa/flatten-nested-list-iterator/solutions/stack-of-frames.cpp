class NestedIterator {
public:
    NestedIterator(vector<NestedInteger>& nestedList) : root(std::move(nestedList)) {
        frames.push_back(Frame{&root, 0});
    }

    bool hasNext() {
        while (!frames.empty()) {
            Frame& top = frames.back();
            if (top.at == top.items->size()) {
                frames.pop_back();
                continue;
            }
            const NestedInteger& item = (*top.items)[top.at];
            if (item.isInteger()) return true;
            top.at++;  // pass the sublist before stepping into it
            frames.push_back(Frame{&item.getList(), 0});
        }
        return false;
    }

    int next() {
        hasNext();
        Frame& top = frames.back();
        return (*top.items)[top.at++].getInteger();
    }

private:
    // A list we are inside, and how many of its items are passed.
    struct Frame {
        const vector<NestedInteger>* items;
        size_t at;
    };
    vector<NestedInteger> root;  // taken over from the caller, so the frames point into a list we own
    vector<Frame> frames;
};
