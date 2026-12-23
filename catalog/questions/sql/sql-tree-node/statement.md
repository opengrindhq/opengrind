A choir is split into sections, and a section can sit inside another section. Each row of `sections` is one section. `sits_under` holds the `section_id` of the section directly above it, or NULL when nothing is above it.

Every `sits_under` that is not NULL is the `section_id` of a row in `sections`. No section sits inside itself, directly or through other sections. The table may be empty.

Label each section with one of three kinds:

- `Root`: nothing is above it, even when nothing is inside it.
- `Inner`: something is above it, and at least one section sits inside it.
- `Leaf`: something is above it, and nothing sits inside it.

## Output

Three columns: `section_id`, `section_name`, `node_type`, where `node_type` is the kind. One row for each section, in ascending order of `section_id`.
