# PostGuy 迭代优化1

## 按钮调整
* 菜单栏增加“新建”按钮，位于菜单栏最左侧
* 原菜单栏最左侧的“发送”移动到URL输入框的右侧
* 原菜单栏的“保存”按钮移动到URL输入框上方，按钮旁有向下小箭头的按钮，点击后在保存按钮下悬浮显示“另存为”按钮，点击另存为。
* “请出”按钮放到“保存”按钮旁边

## 保存功能优化
* 在URL栏上展示保存的路径和名字
* 点击“保存”之后，如果是已保存的直接保存，如果是未保存的先弹窗的选择collections一栏改为下拉选择框
* “另存为”同未保存的一样

## Headers优化
* 增加checkbox，勾选后会在发送时携带；未勾选的在发送时不会放到headers中
* 选中行右键菜单增加删除
* 行最右增加删除行按钮，用减号符号

## 增加Tabs分页
* Tab标题Title用保存的名字
* 没保存的用<新建>

## Body优化
* Body可选择content-type, 根据content-type切换Body输入框的展示
* content-type为application/json时，展示为多文本输入框，支持JSON格式化展示
* content-type为application/x-www-form-urlencoded时，展示为表格输入，同Headers支持增、删、改、选择发送
* 支持form，展示为表格输入，同Headers支持增、删、改、选择发送，但多了一项选择文件发送的功能

## Response优化
* Response的Status、Headers、Body单独用一个框框起来，可收纳

